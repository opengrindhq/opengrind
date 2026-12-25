#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findArray(vector<int>& pref) {
        vector<int> arr;
        for (size_t i = 0; i < pref.size(); i++) {
            // XOR every element found so far, then pick the element that turns that value into pref[i].
            int running = 0;
            for (int x : arr) {
                running ^= x;
            }
            int element = pref[i] ^ running;
            arr.push_back(element);
        }
        return arr;
    }
};
