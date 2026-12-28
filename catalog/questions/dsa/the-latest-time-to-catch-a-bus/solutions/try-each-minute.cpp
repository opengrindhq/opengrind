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
        unordered_set<int> taken(people.begin(), people.end());
        int minute = departures.back() + 1;
        bool seat = false;
        while (!seat) {
            minute--;
            bool isFree = !taken.count(minute);
            if (isFree) {
                vector<int> queue = people;
                auto place = lower_bound(queue.begin(), queue.end(), minute);
                int ahead = (int)(place - queue.begin());
                queue.insert(place, minute);
                int boarded = countBoarded(departures, queue, capacity);
                seat = ahead < boarded;  // the first `boarded` people in the queue get on
            }
        }
        return minute;
    }

private:
    int countBoarded(const vector<int>& departures, const vector<int>& queue, int capacity) {
        int boarded = 0;
        for (int bus : departures) {
            int load = 0;
            while (boarded < (int)queue.size() && queue[boarded] <= bus && load < capacity) {
                boarded++;
                load++;
            }
        }
        return boarded;
    }
};
