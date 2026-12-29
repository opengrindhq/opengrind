#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int miceAndCheese(vector<int>& reward1, vector<int>& reward2, int k) {
        // Let the second mouse eat everything, and note what each cheese would gain by switching.
        int allSecond = 0;
        vector<int> gains;
        for (int i = 0; i < (int)reward1.size(); i++) {
            int a = reward1[i], b = reward2[i];
            allSecond += b;
            int gain = a - b;
            gains.push_back(gain);
        }
        // Then switch the k cheeses with the biggest gains.
        vector<int> biggest = gains;
        sort(biggest.begin(), biggest.end(), greater<int>());
        int total = allSecond;
        for (int j = 0; j < k; j++) {
            int taken = biggest[j];
            total += taken;
        }
        return total;
    }
};
