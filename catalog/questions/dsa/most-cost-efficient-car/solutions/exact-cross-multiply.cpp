#include <vector>
using namespace std;

class Solution {
public:
    int mostCostEfficientCar(vector<int>& petrol, vector<int>& diesel) {
        long long pa = petrol[0], ma = petrol[1], ka = petrol[2], fa = petrol[3], da = petrol[4];
        long long pb = diesel[0], mb = diesel[1], kb = diesel[2], fb = diesel[3], db = diesel[4];
        long long totalA = (pa + 6 * ma) * ka + 6 * da * fa;
        long long totalB = (pb + 6 * mb) * kb + 6 * db * fb;
        long long left = totalA * kb;
        long long right = totalB * ka;
        if (left < right) return 0;
        if (left > right) return 1;
        return -1;
    }
};
