#include <unordered_map>
#include <vector>
using namespace std;

class FindSumPairs {
    unordered_map<int, int> count1;  // how many positions of nums1 hold each value
    vector<int> nums2;
    unordered_map<int, int> count2;  // how many positions of nums2 hold each value

public:
    FindSumPairs(vector<int>& nums1, vector<int>& nums2) : nums2(nums2) {
        for (int x : nums1) count1[x]++;
        for (int x : this->nums2) count2[x]++;
    }

    void add(int index, int val) {
        int old = nums2[index];
        int changed = old + val;
        nums2[index] = changed;
        count2[old]--;
        count2[changed]++;
    }

    int count(int tot) {
        long long total = 0;
        for (const auto &entry : count1) {
            int x = entry.first, times = entry.second;
            int need = tot - x;  // the only value that pairs with x
            auto it = count2.find(need);
            int partners = it == count2.end() ? 0 : it->second;
            long long pairs = (long long)times * partners;
            total += pairs;
        }
        return (int)total;
    }
};
