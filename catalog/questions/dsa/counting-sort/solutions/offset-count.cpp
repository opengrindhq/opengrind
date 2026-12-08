#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countingSort(vector<int>& arr) {
        int lo = *min_element(arr.begin(), arr.end());
        int hi = *max_element(arr.begin(), arr.end());
        vector<int> counts(hi - lo + 1, 0);
        for (int x : arr) counts[x - lo]++;
        vector<int> out;
        out.reserve(arr.size());
        for (int i = 0; i < (int)counts.size(); i++)
            for (int c = 0; c < counts[i]; c++) out.push_back(i + lo);
        return out;
    }
};
