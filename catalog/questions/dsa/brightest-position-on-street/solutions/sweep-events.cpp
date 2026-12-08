#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int brightestPosition(vector<int>& positions, vector<int>& ranges) {
        map<int, int> changes;
        for (size_t i = 0; i < positions.size(); i++) {
            changes[positions[i] - ranges[i]] += 1;
            changes[positions[i] + ranges[i] + 1] -= 1;
        }
        int count = 0, best = -1, answer = 0;
        for (auto& [x, delta] : changes) {
            count += delta;
            if (count > best) {
                best = count;
                answer = x;
            }
        }
        return answer;
    }
};
