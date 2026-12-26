#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctCounts(vector<int>& arr, int k) {
        unordered_map<int, int> counts;  // each value in the window -> how many copies are inside
        for (int i = 0; i < k; i++) {
            int joining = arr[i];
            counts[joining]++;
        }
        vector<int> result;
        result.push_back((int)counts.size());
        for (int i = k; i < (int)arr.size(); i++) {
            int leaving = arr[i - k];
            if (--counts[leaving] == 0) counts.erase(leaving);  // the last copy left
            int joining = arr[i];
            counts[joining]++;
            result.push_back((int)counts.size());
        }
        return result;
    }
};
