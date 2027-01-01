#include <vector>
using namespace std;

class Solution {
public:
    long long goodTriplets(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size();
        vector<int> pos1(n), pos2(n);
        for (int i = 0; i < n; i++) {
            pos1[nums1[i]] = i;
            pos2[nums2[i]] = i;
        }
        long long total = 0;
        for (int mid = 0; mid < n; mid++) {
            vector<int> before; // values that come before mid in both arrays
            vector<int> after;  // values that come after mid in both arrays
            for (int v = 0; v < n; v++) {
                if (pos1[v] < pos1[mid] && pos2[v] < pos2[mid]) before.push_back(v);
                else if (pos1[v] > pos1[mid] && pos2[v] > pos2[mid]) after.push_back(v);
            }
            long long left = before.size();
            long long right = after.size();
            total += left * right;
        }
        return total;
    }
};
