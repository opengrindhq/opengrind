#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> powerfulIntegers(int x, int y, int bound) {
        vector<int> px = powers(x, bound), py = powers(y, bound);
        unordered_set<int> lookup(py.begin(), py.end());
        vector<int> found;
        for (int v = 1; v <= bound; v++) {
            for (int a : px) {
                int rest = v - a;
                if (lookup.count(rest)) {
                    found.push_back(v);
                    break;
                }
            }
        }
        return found;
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
