#include <vector>
using namespace std;

class Solution {
public:
    int countMonsters(int levels, int modulus) {
        vector<int> current = {2};  // the power of every monster in the level before
        long long total = 1;
        for (int level = 2; level <= levels; level++) {
            vector<int> following;  // the power of every monster in this level
            for (int power : current) {
                int produced = (power * power + 1) % modulus;
                for (int child = 0; child < produced; child++)
                    following.push_back(child);
                total += produced;
            }
            current = following;
        }
        return (int)(total % modulus);
    }
};
