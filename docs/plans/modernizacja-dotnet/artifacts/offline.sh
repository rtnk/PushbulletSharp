#!/bin/sh
# Uruchamia komendę bez dostępu do sieci (tylko loopback) i bez klucza API.
# Użycie: sh offline.sh dotnet test --no-build
unset PUSHBULLET_TEST_API_KEY
exec unshare -rn sh -c '
python3 -I -c "
import fcntl,socket,struct
s=socket.socket(socket.AF_INET,socket.SOCK_DGRAM)
fcntl.ioctl(s,0x8914,struct.pack(\"16sH14s\",b\"lo\",0x41,b\"\"))" || exit 97
exec "$@"' sh "$@"
