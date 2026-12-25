#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findArray(vector<int>& pref) {
        vector<int> arr(pref.size());
        arr[0] = pref[0];
        for (size_t i = 1; i < pref.size(); i++) {
            int previous = pref[i - 1];
            int element = pref[i] ^ previous;
            arr[i] = element;
        }
        return arr;
    }
};
