#include <vector>
using namespace std;

class Solution {
public:
    vector<int> beautifulArray(int n) {
        vector<int> arr = {1};
        while ((int)arr.size() < n) {
            // Both copies keep the order of arr, so neither has a number halfway between two others.
            vector<int> odds, evens;
            for (int x : arr) {
                odds.push_back(2 * x - 1);
                evens.push_back(2 * x);
            }
            // Halfway between an odd and an even number is never whole, so the two blocks can sit side by side.
            arr.clear();
            for (int v : odds) {
                if (v <= n) arr.push_back(v);
            }
            for (int v : evens) {
                if (v <= n) arr.push_back(v);
            }
        }
        return arr;
    }
};
