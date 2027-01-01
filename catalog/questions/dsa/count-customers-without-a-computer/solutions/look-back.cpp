#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countTurnedAway(vector<int>& arr, int k) {
        vector<int> seated;
        int turned = 0;
        for (int i = 0; i < (int)arr.size(); i++) {
            int v = arr[i];
            bool arrived = false;
            int checked = 0;
            for (int j = 0; j < i; j++) {
                checked++;
                if (arr[j] == v) {
                    arrived = true;
                    break;
                }
            }
            if (!arrived) {
                if ((int)seated.size() < k) seated.push_back(v);
                else turned++;
            } else {
                auto spot = find(seated.begin(), seated.end(), v);
                if (spot != seated.end()) seated.erase(spot);
            }
        }
        return turned;
    }
};
