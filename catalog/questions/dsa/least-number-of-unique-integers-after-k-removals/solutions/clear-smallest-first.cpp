#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int findLeastNumOfUniqueInts(vector<int>& arr, int k) {
        unordered_map<int, int> counts;
        for (int x : arr) {
            counts[x]++;
        }
        vector<int> sizes;
        for (auto& entry : counts) {
            sizes.push_back(entry.second);
        }
        sort(sizes.begin(), sizes.end());
        int unique = (int)sizes.size();
        for (int size : sizes) {
            if (size > k) {
                break;
            }
            k -= size;
            unique--;
        }
        return unique;
    }
};
