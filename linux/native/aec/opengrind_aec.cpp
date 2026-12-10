#include <algorithm>
#include <cmath>
#include <cstdint>
#include <cstring>
#include <memory>
#include <webrtc/modules/audio_processing/include/audio_processing.h>
#include <webrtc/modules/interface/module_common_types.h>

#define OG_EXPORT __attribute__((visibility("default")))

namespace {

struct AecContext {
    std::unique_ptr<webrtc::AudioProcessing> apm;
    int sample_rate;
    size_t frame_samples;
};

inline int16_t float_to_s16(float v) {
    if (!std::isfinite(v)) return 0;
    const float clamped = std::max(-1.0f, std::min(1.0f, v));
    return static_cast<int16_t>(std::lround(clamped * 32767.0f));
}

} // namespace

extern "C" {

OG_EXPORT void* og_aec_create(int sample_rate) {
    try {
        if (sample_rate != 8000 && sample_rate != 16000 && sample_rate != 32000 && sample_rate != 48000) {
            return nullptr;
        }
        webrtc::Config config;
        config.Set<webrtc::ExtendedFilter>(new webrtc::ExtendedFilter(true));
        config.Set<webrtc::DelayAgnostic>(new webrtc::DelayAgnostic(true));

        std::unique_ptr<webrtc::AudioProcessing> apm(webrtc::AudioProcessing::Create(config));
        if (!apm) return nullptr;

        webrtc::ProcessingConfig proc_config;
        const webrtc::StreamConfig stream_cfg(sample_rate, 1);
        proc_config.streams[webrtc::ProcessingConfig::kInputStream] = stream_cfg;
        proc_config.streams[webrtc::ProcessingConfig::kOutputStream] = stream_cfg;
        proc_config.streams[webrtc::ProcessingConfig::kReverseInputStream] = stream_cfg;
        proc_config.streams[webrtc::ProcessingConfig::kReverseOutputStream] = stream_cfg;
        if (apm->Initialize(proc_config) != webrtc::AudioProcessing::kNoError) {
            return nullptr;
        }

        apm->high_pass_filter()->Enable(true);
        apm->echo_cancellation()->enable_drift_compensation(false);
        apm->echo_cancellation()->set_suppression_level(webrtc::EchoCancellation::kHighSuppression);
        apm->echo_cancellation()->Enable(true);

        return new AecContext{
            std::move(apm),
            sample_rate,
            static_cast<size_t>(sample_rate / 100),
        };
    } catch (...) {
        return nullptr;
    }
}

OG_EXPORT int og_aec_process_render(void* handle, const float* samples_160) {
    try {
        if (!handle || !samples_160) return -1;
        auto* ctx = static_cast<AecContext*>(handle);
        webrtc::AudioFrame frame;
        frame.sample_rate_hz_ = ctx->sample_rate;
        frame.num_channels_ = 1;
        frame.samples_per_channel_ = ctx->frame_samples;
        for (size_t i = 0; i < ctx->frame_samples; ++i) {
            frame.data_[i] = float_to_s16(samples_160[i]);
        }
        return ctx->apm->ProcessReverseStream(&frame);
    } catch (...) {
        return -1;
    }
}

OG_EXPORT int og_aec_process_capture(void* handle, const float* mic_160, float* out_160) {
    try {
        if (!handle || !mic_160 || !out_160) return -1;
        auto* ctx = static_cast<AecContext*>(handle);
        webrtc::AudioFrame frame;
        frame.sample_rate_hz_ = ctx->sample_rate;
        frame.num_channels_ = 1;
        frame.samples_per_channel_ = ctx->frame_samples;
        for (size_t i = 0; i < ctx->frame_samples; ++i) {
            frame.data_[i] = float_to_s16(mic_160[i]);
        }
        ctx->apm->set_stream_delay_ms(0);
        const int rc = ctx->apm->ProcessStream(&frame);
        if (rc != 0) return rc;
        for (size_t i = 0; i < ctx->frame_samples; ++i) {
            out_160[i] = static_cast<float>(frame.data_[i]) / 32768.0f;
        }
        return 0;
    } catch (...) {
        return -1;
    }
}

OG_EXPORT void og_aec_destroy(void* handle) {
    try {
        delete static_cast<AecContext*>(handle);
    } catch (...) { }
}

} // extern "C"
