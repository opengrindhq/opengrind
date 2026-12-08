#include <vector>
using namespace std;

class Solution {
public:
    vector<int> checkPresence(vector<int>& arr, vector<int>& queries) {
        vector<int> out;
        for (int x : queries) {
            int lo = 0, hi = (int)arr.size() - 1, found = 0;
            while (lo <= hi) {
                int mid = lo + (hi - lo) / 2;
                if (arr[mid] == x) {
                    found = 1;
                    break;
                }
                if (arr[mid] < x) lo = mid + 1;
                else hi = mid - 1;
            }
            out.push_back(found);
        }
        return out;
    }
};
