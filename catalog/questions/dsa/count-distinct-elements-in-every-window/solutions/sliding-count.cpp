#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctCounts(vector<int>& arr, int k) {
        unordered_map<int, int> counts;
        for (int i = 0; i < k; i++) counts[arr[i]]++;
        vector<int> result;
        result.push_back((int)counts.size());
        for (int i = k; i < (int)arr.size(); i++) {
            int out = arr[i - k];
            if (--counts[out] == 0) counts.erase(out);
            counts[arr[i]]++;
            result.push_back((int)counts.size());
        }
        return result;
    }
};
