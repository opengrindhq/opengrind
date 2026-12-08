#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    int b;
    vector<int> left;
    unordered_map<long long, int> memo;

    int best(int served) {
        long long key = 0;
        for (int s = 0; s < b; s++) key = key * 31 + left[s];
        auto found = memo.find(key);
        if (found != memo.end()) return found->second;
        int result = 0;
        for (int size = 1; size < b; size++) {
            if (left[size] > 0) {
                left[size]--;
                int gain = served == 0 ? 1 : 0;
                result = max(result, gain + best((served + size) % b));
                left[size]++;
            }
        }
        memo[key] = result;
        return result;
    }

public:
    int maxHappyGroups(int batchSize, vector<int>& groups) {
        b = batchSize;
        left.assign(b, 0);
        for (int g : groups) left[g % b]++;
        int happy = left[0];
        left[0] = 0;
        memo.clear();
        return happy + best(0);
    }
};
