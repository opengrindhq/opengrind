#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumTotalCost(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size();
        // Every matching index has to change, so its index is paid. Count which value the matches hold.
        unordered_map<int, int> counts;
        long long total = 0;
        int matches = 0, common = 0, most = 0;
        for (int i = 0; i < n; i++) {
            int value = nums1[i];
            if (value == nums2[i]) {
                total += i;
                matches++;
                counts[value]++;
                if (counts[value] > most) {
                    common = value;
                    most = counts[value];
                }
            }
        }
        // Each match holding the common value needs a place for it. The other matches are such places.
        int others = matches - most;
        int needed = most - others;
        if (needed <= 0) return total;
        // A helper gives another value away and takes the common one, so neither row may hold it there.
        for (int j = 0; j < n; j++) {
            int value = nums1[j];
            if (value != nums2[j] && value != common && nums2[j] != common) {
                total += j;
                needed--;
                if (needed == 0) return total;
            }
        }
        return -1;
    }
};
