#include <vector>
using namespace std;

class Solution {
public:
    vector<int> beautifulArray(int n) {
        vector<int> arr = {1};
        while ((int)arr.size() < n) {
            // Odd copies first, then even copies: a block of one parity never has a middle value from the other.
            vector<int> next;
            for (int x : arr) {
                if (2 * x - 1 <= n) next.push_back(2 * x - 1);
            }
            for (int x : arr) {
                if (2 * x <= n) next.push_back(2 * x);
            }
            arr = next;
        }
        return arr;
    }
};
