#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int timeRequiredToBuy(vector<int>& tickets, int k) {
        vector<pair<int, int>> queue;
        for (int i = 0; i < (int)tickets.size(); i++) {
            queue.push_back({i, tickets[i]});
        }
        int head = 0;
        int seconds = 0;
        while (true) {
            auto [person, left] = queue[head];
            head++;
            seconds++;
            if (person == k && left == 1) {
                return seconds;
            }
            if (left > 1) {
                queue.push_back({person, left - 1});
            }
        }
    }
};
