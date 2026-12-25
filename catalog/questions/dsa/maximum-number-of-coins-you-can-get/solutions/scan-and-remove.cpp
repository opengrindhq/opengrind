#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int maxCoins(vector<int>& piles) {
        vector<int> arr = piles;
        int total = 0;
        int rounds = arr.size() / 3;

        for (int r = 0; r < rounds; r++) {
            int mx1 = *max_element(arr.begin(), arr.end());  // the first participant's pile
            arr.erase(find(arr.begin(), arr.end(), mx1));
            int mx2 = *max_element(arr.begin(), arr.end());  // yours
            arr.erase(find(arr.begin(), arr.end(), mx2));
            total += mx2;
            int mn = *min_element(arr.begin(), arr.end());  // the third participant's pile
            arr.erase(find(arr.begin(), arr.end(), mn));
        }

        return total;
    }
};
