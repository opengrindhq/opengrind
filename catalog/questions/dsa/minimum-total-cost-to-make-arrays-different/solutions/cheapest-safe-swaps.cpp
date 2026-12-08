#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumTotalCost(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size();
        vector<int> matching;
        for (int i = 0; i < n; i++) {
            if (nums1[i] == nums2[i]) matching.push_back(i);
        }
        if (matching.empty()) return 0;
        map<int, int> counts;
        for (int i : matching) counts[nums1[i]]++;
        int common = -1, most = 0;
        for (auto& kv : counts) {
            if (kv.second > most) {
                most = kv.second;
                common = kv.first;
            }
        }
        long long total = 0;
        for (int i : matching) total += i;
        long long needed = 2LL * most - (long long)matching.size();
        if (needed <= 0) return total;
        for (int j = 0; j < n; j++) {
            if (nums1[j] != nums2[j] && nums1[j] != common && nums2[j] != common) {
                total += j;
                needed--;
                if (needed == 0) return total;
            }
        }
        return -1;
    }
};
