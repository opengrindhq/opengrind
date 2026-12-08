// The Dock's plug-in for OpenGrind: while the app is closed, the Dock shows the
// icon of the colour theme the app last saved, instead of the bundle's icon. The Dock loads it
// from Contents/PlugIns because the app's Info.plist names it under NSDockTilePlugIn.
// While the app runs, the app sets its own icon; this only covers the closed app.
// Built and signed by scripts/build-app.sh.
#import <AppKit/AppKit.h>

// Both names match AppIcon.swift.
static NSString *const ThemeKey = @"dockIconTheme";
static NSString *const ChangedNotification = @"dev.opengrind.dockIconChanged";
// The SwiftPM resource bundle that holds Themes/Icons/<id>.png, inside the app's Contents/Resources.
static NSString *const ResourceBundle = @"OpenGrind_OpenGrindApp.bundle";

@interface OpenGrindDockTile : NSObject <NSDockTilePlugIn>
@property (strong) NSDockTile *tile;
@end

@implementation OpenGrindDockTile

// <App>.app/Contents/PlugIns/<this>.docktileplugin, so the app is three folders up.
- (NSBundle *)hostBundle {
    NSURL *url = [[NSBundle bundleForClass:[self class]] bundleURL];
    for (int i = 0; i < 3; i++) url = [url URLByDeletingLastPathComponent];
    return [NSBundle bundleWithURL:url];
}

// The saved theme's picture, or nil for the bundle's icon (nothing saved, or no such picture).
- (NSImage *)themeImage {
    NSBundle *host = [self hostBundle];
    NSString *hostID = host.bundleIdentifier;
    if (hostID == nil) return nil;
    CFPreferencesAppSynchronize((__bridge CFStringRef)hostID);
    id value = CFBridgingRelease(CFPreferencesCopyAppValue((__bridge CFStringRef)ThemeKey, (__bridge CFStringRef)hostID));
    if (![value isKindOfClass:[NSString class]] || [value length] == 0) return nil;
    NSURL *resources = [host.resourceURL URLByAppendingPathComponent:ResourceBundle];
    NSURL *url = [[NSBundle bundleWithURL:resources] URLForResource:value withExtension:@"png" subdirectory:@"Themes/Icons"];
    return url ? [[NSImage alloc] initWithContentsOfURL:url] : nil;
}

- (void)update {
    NSDockTile *tile = self.tile;
    if (tile == nil) return;
    NSImage *image = [self themeImage];
    if (image) {
        NSImageView *view = [NSImageView imageViewWithImage:image];
        view.imageScaling = NSImageScaleProportionallyUpOrDown;
        view.frame = NSMakeRect(0, 0, tile.size.width, tile.size.height);
        tile.contentView = view;
    } else {
        tile.contentView = nil;
    }
    [tile display];
}

- (void)changed:(NSNotification *)note {
    dispatch_async(dispatch_get_main_queue(), ^{ [self update]; });
}

// The Dock calls this with its tile when it loads the plug-in, and with nil when it lets it go.
- (void)setDockTile:(NSDockTile *)dockTile {
    NSDistributedNotificationCenter *center = [NSDistributedNotificationCenter defaultCenter];
    [center removeObserver:self];
    self.tile = dockTile;
    if (dockTile == nil) return;
    [center addObserver:self selector:@selector(changed:) name:ChangedNotification
                 object:[self hostBundle].bundleIdentifier suspensionBehavior:NSNotificationSuspensionBehaviorDeliverImmediately];
    [self update];
}

- (void)dealloc {
    [[NSDistributedNotificationCenter defaultCenter] removeObserver:self];
}

@end
