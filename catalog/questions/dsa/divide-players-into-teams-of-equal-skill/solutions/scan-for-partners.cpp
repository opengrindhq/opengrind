#include <vector>
using namespace std;

class Solution {
public:
    long long dividePlayers(vector<int>& skill) {
        int teams = skill.size() / 2;
        int everyone = 0;
        for (int s : skill) everyone += s;
        if (everyone % teams != 0) return -1;
        int target = everyone / teams;
        vector<int> left = skill;
        long long total = 0;
        while (!left.empty()) {
            int player = left.back();
            left.pop_back();
            int need = target - player;
            int partner = -1;
            for (int k = 0; k < (int)left.size(); k++) {
                if (left[k] == need) {
                    partner = k;
                    break;
                }
            }
            if (partner < 0) return -1;
            left.erase(left.begin() + partner);
            long long product = (long long)player * need;
            total += product;
        }
        return total;
    }
};
