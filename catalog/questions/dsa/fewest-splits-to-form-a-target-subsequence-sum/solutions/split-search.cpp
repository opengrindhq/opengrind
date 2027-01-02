#include <algorithm>
#include <functional>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int target) {
        long long total = 0;
        for (int v : nums) total += v;
        if (total < target) return -1;
        vector<int> first = nums;
        sort(first.begin(), first.end(), greater<int>());
        vector<vector<int>> lists = {first};  // every list reached
        vector<int> used = {0};               // how many splits each one took
        set<vector<int>> seen = {first};
        for (size_t at = 0; at < lists.size(); at++) {
            vector<int> numbers = lists[at];
            int splits = used[at];
            // Biggest first, take whatever fits. With powers of two this finds the sum if there is one.
            int shortBy = target;
            for (int v : numbers)
                if (v <= shortBy) shortBy -= v;
            if (shortBy == 0) return splits;
            for (size_t i = 0; i < numbers.size(); i++) {
                int v = numbers[i];
                if (v > 1 && (i + 1 == numbers.size() || numbers[i + 1] != v)) {
                    // Halving the last copy of a size keeps the list in order.
                    vector<int> after = numbers;
                    after[i] = v / 2;
                    after.insert(after.begin() + i + 1, v / 2);
                    if (seen.insert(after).second) {
                        lists.push_back(after);
                        used.push_back(splits + 1);
                    }
                }
            }
        }
        return -1;
    }
};
