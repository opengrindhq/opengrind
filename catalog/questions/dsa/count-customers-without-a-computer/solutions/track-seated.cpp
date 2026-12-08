#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countTurnedAway(vector<int>& arr, int k) {
        unordered_set<int> arrived, seated;
        int turned = 0;
        for (int v : arr) {
            if (!arrived.count(v)) {
                arrived.insert(v);
                if ((int)seated.size() < k) seated.insert(v);
                else turned++;
            } else {
                seated.erase(v);
            }
        }
        return turned;
    }
};
