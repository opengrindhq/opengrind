// Every zone the service knows, and which one a point belongs to.
#pragma once

#include <cstdint>
#include <memory>
#include <string>
#include <unordered_map>
#include <vector>

#include "checks.hpp"
#include "zone.hpp"

class ZoneRegistry {
public:
    std::shared_ptr<Zone> add(const std::string& zoneId, const std::vector<std::vector<int>>& corners) {
        checks::checkZone(zoneId, corners, byId_);
        auto zone = std::make_shared<Zone>(zoneId, corners);
        byId_[zoneId] = zone;
        order_.push_back(zone);
        return zone;
    }

    const Zone* get(const std::string& zoneId) const {
        auto it = byId_.find(zoneId);
        return it == byId_.end() ? nullptr : it->second.get();
    }

    // Every zone the point (x, y) is in.
    std::vector<const Zone*> containing(int x, int y) const {
        std::vector<const Zone*> found;
        for (const auto& zone : order_) {
            if (zone->contains(x, y)) found.push_back(zone.get());
        }
        return found;
    }

    // The zone the point (x, y) belongs to, or nullptr when no zone covers it.
    //
    // Zones may overlap, as when a campus has its own zone inside a district's. The smaller zone is
    // the more specific one, so it wins; of two the same size, the smaller id wins.
    const Zone* find(int x, int y) const {
        const Zone* best = nullptr;
        for (const Zone* zone : containing(x, y)) {
            if (best == nullptr || zone->size < best->size || (zone->size == best->size && zone->id < best->id)) {
                best = zone;
            }
        }
        return best;
    }

    // The other zones whose box overlaps this zone's: the ones to look at by eye when a zone is
    // drawn, in case two kitchens now share a street they shouldn't.
    std::vector<std::string> near(const std::string& zoneId) const {
        const Zone* zone = get(zoneId);
        std::vector<std::string> out;
        for (const auto& other : order_) {
            if (other.get() != zone && other->box.overlaps(zone->box)) out.push_back(other->id);
        }
        return out;
    }

    std::size_t size() const { return order_.size(); }

private:
    std::unordered_map<std::string, std::shared_ptr<Zone>> byId_;
    std::vector<std::shared_ptr<Zone>> order_;  // in the order they were added
};
