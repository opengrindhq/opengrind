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
    // The side of one square of the lookup grid, in metres.
    static constexpr int CELL = 1000;

    std::shared_ptr<Zone> add(const std::string& zoneId, const std::vector<std::vector<int>>& corners) {
        checks::checkZone(zoneId, corners, byId_);
        auto zone = std::make_shared<Zone>(zoneId, corners);
        byId_[zoneId] = zone;
        order_.push_back(zone);
        built_ = false;
        return zone;
    }

    const Zone* get(const std::string& zoneId) const {
        auto it = byId_.find(zoneId);
        return it == byId_.end() ? nullptr : it->second.get();
    }

    // Every zone the point (x, y) is in.
    std::vector<const Zone*> containing(int x, int y) {
        if (!built_) buildGrid();
        std::vector<const Zone*> found;
        auto it = grid_.find(key(floorDiv(x), floorDiv(y)));
        if (it != grid_.end()) {
            for (const Zone* zone : it->second) {
                if (zone->contains(x, y)) found.push_back(zone);
            }
        }
        return found;
    }

    // The zone the point (x, y) belongs to, or nullptr when no zone covers it.
    //
    // Zones may overlap, as when a campus has its own zone inside a district's. The smaller zone is
    // the more specific one, so it wins; of two the same size, the smaller id wins.
    const Zone* find(int x, int y) {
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
    // Floor division, so a square of negative coordinates is as wide as any other.
    static long long floorDiv(int v) {
        long long q = v / CELL;
        if (v % CELL != 0 && v < 0) q--;
        return q;
    }

    static std::uint64_t key(long long column, long long row) {
        return (static_cast<std::uint64_t>(static_cast<std::uint32_t>(column)) << 32) | static_cast<std::uint32_t>(row);
    }

    // Lists every zone in every square its box reaches.
    void buildGrid() {
        grid_.clear();
        for (const auto& zone : order_) {
            const Box& box = zone->box;
            for (long long column = floorDiv(box.minX); column <= floorDiv(box.maxX); column++) {
                for (long long row = floorDiv(box.minY); row <= floorDiv(box.maxY); row++) {
                    grid_[key(column, row)].push_back(zone.get());
                }
            }
        }
        built_ = true;
    }

    bool built_ = false;
    std::unordered_map<std::uint64_t, std::vector<Zone*>> grid_;  // square -> zones whose box reaches it
    std::unordered_map<std::string, std::shared_ptr<Zone>> byId_;
    std::vector<std::shared_ptr<Zone>> order_;  // in the order they were added
};
