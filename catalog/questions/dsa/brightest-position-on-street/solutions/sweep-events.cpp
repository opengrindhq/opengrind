#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int brightestPosition(vector<int>& positions, vector<int>& ranges) {
        map<int, int> changes;
        for (size_t i = 0; i < positions.size(); i++) {
            int first = positions[i] - ranges[i];
            int dark = positions[i] + ranges[i] + 1; // the last lit spot still counts, so go one past it
            changes[first] += 1;
            changes[dark] -= 1;
        }
        int count = 0, best = -1, answer = 0;
        for (auto& [x, change] : changes) {
            count += change;
            if (count > best) { // a tie keeps the smaller spot
                best = count;
                answer = x;
            }
        }
        return answer;
    }
};
