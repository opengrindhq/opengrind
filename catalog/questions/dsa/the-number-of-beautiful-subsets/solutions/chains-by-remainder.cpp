#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int beautifulSubsets(vector<int>& nums, int k) {
        map<int, long long> copies;
        for (int x : nums) copies[x]++;
        map<int, vector<int>> chains;
        for (auto& entry : copies) chains[entry.first % k].push_back(entry.first);
        long long answer = 1;
        for (auto& chain : chains) {
            vector<int>& values = chain.second;
            // Ways so far along this line: the last value is left out, or it is picked.
            long long leftOut = 1, picked = 0;
            int previous = -1;  // every value is at least 1, so -1 means "none yet"
            for (int value : values) {
                long long ways = (1LL << copies[value]) - 1;
                long long newPicked;
                if (previous != -1 && previous + k == value) newPicked = leftOut * ways;
                else newPicked = (leftOut + picked) * ways;
                leftOut = leftOut + picked;
                picked = newPicked;
                previous = value;
            }
            answer *= leftOut + picked;
        }
        return (int)(answer - 1);
    }
};
