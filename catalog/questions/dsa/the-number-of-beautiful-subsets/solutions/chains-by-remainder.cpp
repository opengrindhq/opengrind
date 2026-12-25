#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int beautifulSubsets(vector<int>& nums, int k) {
        map<int, int> copies;
        for (int x : nums) copies[x]++;
        // Values exactly k apart share a remainder, so each remainder gets its own line, smallest value first.
        map<int, vector<int>> chains;
        for (auto& entry : copies) {
            int number = entry.first;
            int remainder = number % k;
            chains[remainder].push_back(number);
        }
        long long answer = 1;
        for (auto& chain : chains) {
            vector<int>& values = chain.second;
            // Groups so far along this line: those without the last value, and those with it.
            long long leftOut = 1, picked = 0;
            int previous = -1;  // every value is at least 1, so -1 means "none yet"
            for (int value : values) {
                // Any non-empty set of this value's positions can be picked.
                long long ways = (1LL << copies[value]) - 1;
                long long soFar = leftOut + picked;
                bool clash = previous != -1 && previous + k == value;
                long long allowed = clash ? leftOut : soFar;
                leftOut = soFar;
                picked = allowed * ways;
                previous = value;
            }
            long long lineTotal = leftOut + picked;
            answer *= lineTotal;
        }
        return (int)(answer - 1);
    }
};
