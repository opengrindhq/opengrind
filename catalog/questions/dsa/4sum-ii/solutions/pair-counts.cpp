#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int fourSumCount(vector<int>& nums1, vector<int>& nums2, vector<int>& nums3, vector<int>& nums4) {
        // counts[s] is how many pairs of one number from nums1 and one from nums2 sum to s.
        unordered_map<int, int> counts;
        for (int a : nums1) {
            for (int b : nums2) {
                int first = a + b;
                counts[first]++;
            }
        }
        int tuples = 0;
        for (int c : nums3) {
            for (int d : nums4) {
                int second = c + d;
                int need = -second;  // the only first sum that brings the total to zero
                auto it = counts.find(need);
                int found = it != counts.end() ? it->second : 0;
                tuples += found;
            }
        }
        return tuples;
    }
};
