#include <vector>
using namespace std;

class Solution {
public:
    int journeyEnergy(vector<int>& energy, vector<int>& wind, int startEnergy) {
        long long e = startEnergy;
        for (int i = 0; i + 1 < (int)energy.size(); i++) {
            long long cost = wind[i] > 0 ? 0 : (wind[i] < 0 ? 1 - wind[i] : 1);
            if (e < cost) return -1;
            e = e - cost + energy[i + 1];
        }
        return (int)e;
    }
};
