#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int maximumSum(vector<int>& arr) {
        int n = (int)arr.size();
        int best = arr[0];
        for (int left = 0; left < n; left++) {
            for (int right = left; right < n; right++) {
                int total = 0;
                for (int i = left; i <= right; i++) total += arr[i];
                int most = total;  // the most this part can leave, with or without a deletion
                int gone = -1;     // the place of the value deleted to get there, or -1 for none
                if (right > left) {
                    // Delete each value in turn; two or more values leave at least one behind.
                    for (int drop = left; drop <= right; drop++) {
                        if (total - arr[drop] > most) {
                            most = total - arr[drop];
                            gone = drop;
                        }
                    }
                }
                best = max(best, most);
            }
        }
        return best;
    }
};
