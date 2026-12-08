#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> powerfulIntegers(int x, int y, int bound) {
        vector<int> px = powers(x, bound), py = powers(y, bound);
        set<int> found;
        for (int a : px)
            for (int b : py)
                if (a + b <= bound) found.insert(a + b);
        return vector<int>(found.begin(), found.end());
    }

private:
    vector<int> powers(int base, int bound) {
        vector<int> out;
        for (long long p = 1; p <= bound; p *= base) {
            out.push_back((int)p);
            if (base == 1) break;
        }
        return out;
    }
};
