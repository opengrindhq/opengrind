#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int latestTimeCatchTheBus(vector<int>& buses, vector<int>& passengers, int capacity) {
        vector<int> bus = buses, people = passengers;
        sort(bus.begin(), bus.end());
        sort(people.begin(), people.end());
        int boarded = 0, load = 0, n = (int)people.size();
        for (int departure : bus) {
            load = 0;
            while (boarded < n && people[boarded] <= departure && load < capacity) {
                boarded++;
                load++;
            }
        }
        int time = load < capacity ? bus.back() : people[boarded - 1] - 1;
        unordered_set<int> taken(people.begin(), people.end());
        while (taken.count(time)) time--;
        return time;
    }
};
