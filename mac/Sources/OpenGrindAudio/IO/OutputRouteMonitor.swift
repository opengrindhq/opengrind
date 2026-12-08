import CoreAudio
import Foundation
import OpenGrindCore

/// Which output the interviewer's voice is going to, from CoreAudio's default output device.
///
/// Speakers mean the microphone hears the interviewer (echo), so barge-in must be more careful;
/// headphones mean it can't. AVAudioSession's route API doesn't exist on macOS, so this reads the
/// device's transport type and, for the built-in device, its data source (the headphone jack
/// switches the built-in device's data source from internal speakers to headphones rather than
/// adding a device).
public final class OutputRouteMonitor: @unchecked Sendable {
    // Mutable state is touched only on `queue`, which is also where CoreAudio calls the listeners.
    private let queue = DispatchQueue(label: "OpenGrind.OutputRouteMonitor")
    private var watchedDevice: AudioObjectID = 0
    private var systemListener: AudioObjectPropertyListenerBlock?
    private var deviceListener: AudioObjectPropertyListenerBlock?
    private var lastRoute: OutputRoute = .unknown
    private let onChange: @Sendable (OutputRoute) -> Void

    /// Starts listening; `onChange` is called (on a private queue) when the route changes.
    public init(onChange: @escaping @Sendable (OutputRoute) -> Void) {
        self.onChange = onChange
        queue.sync {
            lastRoute = Self.currentRoute()
            let listener: AudioObjectPropertyListenerBlock = { [weak self] _, _ in self?.defaultDeviceChanged() }
            systemListener = listener
            var address = Self.address(kAudioHardwarePropertyDefaultOutputDevice, scope: kAudioObjectPropertyScopeGlobal)
            AudioObjectAddPropertyListenerBlock(AudioObjectID(kAudioObjectSystemObject), &address, queue, listener)
            watch(device: Self.defaultOutputDevice())
        }
    }

    deinit {
        if let systemListener {
            var address = Self.address(kAudioHardwarePropertyDefaultOutputDevice, scope: kAudioObjectPropertyScopeGlobal)
            AudioObjectRemovePropertyListenerBlock(AudioObjectID(kAudioObjectSystemObject), &address, queue, systemListener)
        }
        unwatchDevice()
    }

    /// The route right now.
    public var route: OutputRoute { queue.sync { lastRoute } }

    private func defaultDeviceChanged() {
        watch(device: Self.defaultOutputDevice())
        publishIfChanged()
    }

    private func publishIfChanged() {
        let route = Self.currentRoute()
        guard route != lastRoute else { return }
        lastRoute = route
        onChange(route)
    }

    private func watch(device: AudioObjectID) {
        unwatchDevice()
        guard device != 0 else { return }
        watchedDevice = device
        let listener: AudioObjectPropertyListenerBlock = { [weak self] _, _ in self?.publishIfChanged() }
        deviceListener = listener
        var address = Self.address(kAudioDevicePropertyDataSource, scope: kAudioDevicePropertyScopeOutput)
        AudioObjectAddPropertyListenerBlock(device, &address, queue, listener)
    }

    private func unwatchDevice() {
        guard watchedDevice != 0, let deviceListener else { return }
        var address = Self.address(kAudioDevicePropertyDataSource, scope: kAudioDevicePropertyScopeOutput)
        AudioObjectRemovePropertyListenerBlock(watchedDevice, &address, queue, deviceListener)
        watchedDevice = 0
        self.deviceListener = nil
    }

    // MARK: - CoreAudio queries

    /// Reads the default output device and classifies it. Safe to call anywhere; it opens nothing.
    public static func currentRoute() -> OutputRoute {
        let device = defaultOutputDevice()
        guard device != 0, let transport = uint32(device, kAudioDevicePropertyTransportType, scope: kAudioObjectPropertyScopeGlobal) else {
            return .unknown
        }
        return classify(
            transportType: transport,
            dataSource: uint32(device, kAudioDevicePropertyDataSource, scope: kAudioDevicePropertyScopeOutput),
            hasInput: hasStreams(device, scope: kAudioDevicePropertyScopeInput)
        )
    }

    /// The rule, separated from CoreAudio for testing.
    ///
    /// - Built-in: headphones if the jack's data source says so, otherwise the laptop speakers.
    /// - Bluetooth: headphones. AirPods are the overwhelmingly likely case; a Bluetooth speaker
    ///   misclassified as headphones costs only a little echo robustness, and VPIO still runs.
    /// - USB: a headset if the device also records, otherwise unknown (DAC, desk speakers).
    /// - HDMI, DisplayPort, AirPlay, Thunderbolt: speakers (monitors, TVs, docks with speakers).
    /// - Aggregate, virtual and anything else: unknown.
    public static func classify(transportType: UInt32, dataSource: UInt32?, hasInput: Bool) -> OutputRoute {
        switch transportType {
        case kAudioDeviceTransportTypeBuiltIn:
            return dataSource == headphonesDataSource ? .headphones : .speakers
        case kAudioDeviceTransportTypeBluetooth, kAudioDeviceTransportTypeBluetoothLE:
            return .headphones
        case kAudioDeviceTransportTypeUSB:
            return hasInput ? .headphones : .unknown
        case kAudioDeviceTransportTypeHDMI, kAudioDeviceTransportTypeDisplayPort,
            kAudioDeviceTransportTypeAirPlay, kAudioDeviceTransportTypeThunderbolt:
            return .speakers
        default:
            return .unknown
        }
    }

    /// `'hdpn'`, the built-in output's data source when headphones are plugged in.
    public static let headphonesDataSource: UInt32 = 0x6864_706E
    /// `'ispk'`, the built-in output's internal-speaker data source.
    public static let internalSpeakerDataSource: UInt32 = 0x6973_706B

    static func defaultOutputDevice() -> AudioObjectID {
        uint32(AudioObjectID(kAudioObjectSystemObject), kAudioHardwarePropertyDefaultOutputDevice, scope: kAudioObjectPropertyScopeGlobal) ?? 0
    }

    private static func address(_ selector: AudioObjectPropertySelector, scope: AudioObjectPropertyScope) -> AudioObjectPropertyAddress {
        AudioObjectPropertyAddress(mSelector: selector, mScope: scope, mElement: kAudioObjectPropertyElementMain)
    }

    private static func uint32(_ object: AudioObjectID, _ selector: AudioObjectPropertySelector, scope: AudioObjectPropertyScope) -> UInt32? {
        var address = address(selector, scope: scope)
        guard AudioObjectHasProperty(object, &address) else { return nil }
        var value: UInt32 = 0
        var size = UInt32(MemoryLayout<UInt32>.size)
        let status = AudioObjectGetPropertyData(object, &address, 0, nil, &size, &value)
        return status == noErr ? value : nil
    }

    private static func hasStreams(_ device: AudioObjectID, scope: AudioObjectPropertyScope) -> Bool {
        var address = address(kAudioDevicePropertyStreams, scope: scope)
        var size: UInt32 = 0
        guard AudioObjectGetPropertyDataSize(device, &address, 0, nil, &size) == noErr else { return false }
        return size > 0
    }
}
