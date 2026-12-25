#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minPatches(vector<int>& nums, int n) {
        // `sums` holds every total from 0 to n that some of the numbers make.
        unordered_set<long long> sums = {0};
        long long gap = 1;
        size_t i = 0;
        int patches = 0;
        while (i < nums.size() || gap <= n) {
            long long x;
            if (i < nums.size()) {
                x = nums[i];
                i++;
            } else {
                x = gap;
                patches++;
            }
            vector<long long> added;
            for (long long s : sums) {
                if (s + x <= n) added.push_back(s + x);
            }
            sums.insert(added.begin(), added.end());
            while (sums.count(gap)) gap++;
        }
        return patches;
    }
};
