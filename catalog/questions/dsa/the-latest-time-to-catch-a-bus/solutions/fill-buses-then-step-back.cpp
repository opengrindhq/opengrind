#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int latestTimeCatchTheBus(vector<int>& buses, vector<int>& passengers, int capacity) {
        vector<int> departures = buses, people = passengers;
        sort(departures.begin(), departures.end());
        sort(people.begin(), people.end());
        int boarded = 0, load = 0, n = (int)people.size();
        for (int bus : departures) {
            load = 0;
            while (boarded < n && people[boarded] <= bus && load < capacity) {
                boarded++;
                load++;
            }
        }
        int time;
        if (load < capacity) {
            time = departures.back();  // the last bus leaves with a seat free
        } else {
            int lastOn = people[boarded - 1];  // got the last seat of the last bus
            time = lastOn - 1;
        }
        unordered_set<int> taken(people.begin(), people.end());
        while (taken.count(time)) time--;
        return time;
    }
};
