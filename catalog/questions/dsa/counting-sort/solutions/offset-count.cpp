#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countingSort(vector<int>& arr) {
        int lo = *min_element(arr.begin(), arr.end());
        int hi = *max_element(arr.begin(), arr.end());
        vector<int> counts(hi - lo + 1, 0);  // one counter for every value from lo to hi
        for (int x : arr) {
            int slot = x - lo;  // the smallest value lands in slot 0
            counts[slot]++;
        }
        vector<int> out;
        out.reserve(arr.size());
        for (int i = 0; i < (int)counts.size(); i++) {
            int copies = counts[i];
            int value = i + lo;  // the shift undone
            for (int c = 0; c < copies; c++) out.push_back(value);
        }
        return out;
    }
};
