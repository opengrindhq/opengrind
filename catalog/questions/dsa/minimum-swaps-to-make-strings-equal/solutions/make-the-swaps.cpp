#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumSwap(string s1, string s2) {
        string top = s1;
        string bottom = s2;
        vector<int> xOverY;
        vector<int> yOverX;
        for (int i = 0; i < (int)top.size(); i++) {
            if (top[i] == 'x' && bottom[i] == 'y') {
                xOverY.push_back(i);
            } else if (top[i] == 'y' && bottom[i] == 'x') {
                yOverX.push_back(i);
            }
        }
        if ((xOverY.size() + yOverX.size()) % 2 != 0) {
            return -1;
        }

        int swaps = 0;
        for (const vector<int>& kind : {xOverY, yOverX}) {
            for (size_t k = 1; k < kind.size(); k += 2) {
                int first = kind[k - 1];
                int second = kind[k];
                swap(top[first], bottom[second]);
                swaps++;
            }
        }

        if (xOverY.size() % 2 != 0) {
            int first = xOverY.back();
            int second = yOverX.back();
            swap(top[first], bottom[first]);
            swaps++;
            swap(top[first], bottom[second]);
            swaps++;
        }
        return swaps;
    }
};
