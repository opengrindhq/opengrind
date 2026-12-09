# dmgbuild's settings for OpenGrind's DMG; scripts/make-dmg.sh passes the app as -D app=… and this folder as -D art=…
# The picture and the icon places go together: background.svg draws its arrow between these two centres.
import os

app = defines["app"]  # noqa: F821 (dmgbuild runs this with defines set)
here = defines["art"]  # noqa: F821

format = "ULMO"  # LZMA: macOS 10.15 and later read it; the app needs 26
filesystem = "APFS"
files = [app]
symlinks = {"Applications": "/Applications"}
icon = os.path.join(here, "VolumeIcon.icns")
background = os.path.join(here, "background.png")  # background@2x.png beside it is picked up for Retina screens

window_rect = ((200, 160), (640, 408))  # the picture plus Finder's 28 pt title bar
default_view = "icon-view"
show_status_bar = False
show_toolbar = False
show_pathbar = False
show_sidebar = False
icon_size = 128
text_size = 13
icon_locations = {os.path.basename(app): (180, 160), "Applications": (460, 160)}
