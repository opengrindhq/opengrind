// DeliveryZones: which zone delivers to an address, and how many orders each zone has had.
//
//     DeliveryZones zones;
//     zones.addZone("old-town", {{0, 0}, {800, 0}, {800, 600}, {0, 600}});
//     zones.zoneAt(400, 300);             // "old-town"
//     zones.placeOrder("o1", 400, 300);   // "old-town"
//     zones.ordersIn("old-town");         // 1
#pragma once

#include <algorithm>
#include <cstdio>
#include <string>
#include <vector>

#include "mapfile.hpp"
#include "orders.hpp"
#include "registry.hpp"

class DeliveryZones {
public:
    // Takes a new zone: its id, and its corners in order around it as {x, y} pairs.
    void addZone(const std::string& zone, const std::vector<std::vector<int>>& corners) {
        registry_.add(zone, corners);
    }

    // The id of the zone that delivers to (x, y), or "" when none does.
    std::string zoneAt(int x, int y) {
        const Zone* found = registry_.find(x, y);
        return found == nullptr ? "" : found->id;
    }

    // Records an order for the address (x, y) and returns the zone it went to, or "".
    std::string placeOrder(const std::string& order, int x, int y) {
        std::string zone = zoneAt(x, y);
        orders_.record(order, zone);
        return zone;
    }

    // How many orders the zone has had.
    int ordersIn(const std::string& zone) {
        return orders_.count(zone);
    }

    // Adds every zone in a file from the map tool, and returns how many there were.
    int loadMap(const std::string& text) {
        std::vector<mapfile::Entry> zones = mapfile::readZones(text);
        for (const auto& entry : zones) registry_.add(entry.zone, entry.corners);
        return static_cast<int>(zones.size());
    }

    // The zones whose box overlaps this zone's, by id.
    std::vector<std::string> neighbours(const std::string& zone) {
        std::vector<std::string> near = registry_.near(zone);
        std::sort(near.begin(), near.end());
        return near;
    }

    // One line about a zone, for the operations team's terminal.
    std::string describe(const std::string& zone) {
        const Zone* found = registry_.get(zone);
        if (found == nullptr) return zone + ": no such zone";
        char area[64];
        std::snprintf(area, sizeof area, "%.2f", found->areaKm2());
        return found->id + ": " + std::to_string(found->corners.size()) + " corners, " + area + " km2, " +
               std::to_string(found->box.width()) + " x " + std::to_string(found->box.height()) + " m, " +
               std::to_string(orders_.count(zone)) + " orders";
    }

    // Counts for the operations team's terminal: zones, orders, turned away, and the busiest three.
    struct Stats {
        std::size_t zones;
        std::size_t orders;
        int turnedAway;
        std::vector<std::string> busiest;
    };

    Stats stats() {
        return {registry_.size(), orders_.size(), orders_.turnedAway(), orders_.busiest(3)};
    }

private:
    ZoneRegistry registry_;
    OrderBook orders_;
};
