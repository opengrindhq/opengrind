#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minHealth(vector<int>& damage, int armor) {
        long long total = 0;
        int biggest = 0;
        for (int hit : damage) {
            total += hit;
            biggest = max(biggest, hit);
        }
        int saved = min(armor, biggest);
        return (int)(total - saved + 1);
    }
};
