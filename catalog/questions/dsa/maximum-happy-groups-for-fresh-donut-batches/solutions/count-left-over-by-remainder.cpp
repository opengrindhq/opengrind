#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    int b;
    unordered_map<long long, int> memo;

    int best(const vector<int>& left, int served) {
        // The counts alone fix `served`, so they are a complete key.
        long long key = 0;
        for (int s = 0; s < b; s++) key = key * 31 + left[s];
        auto found = memo.find(key);
        if (found != memo.end()) return found->second;
        int result = 0;
        for (int size = 1; size < b; size++) {
            if (left[size] > 0) {
                vector<int> rest = left;
                rest[size]--;
                int gain = served == 0 ? 1 : 0;
                int after = (served + size) % b;
                int ahead = best(rest, after);
                int total = gain + ahead;
                result = max(result, total);
            }
        }
        memo[key] = result;
        return result;
    }

public:
    int maxHappyGroups(int batchSize, vector<int>& groups) {
        b = batchSize;
        vector<int> left(b, 0);
        for (int g : groups) {
            int over = g % b;
            left[over]++;
        }
        // Groups that fill whole batches are happy when served first, and they leave the next batch fresh.
        int happy = left[0];
        left[0] = 0;
        memo.clear();
        int answer = happy + best(left, 0);
        return answer;
    }
};
