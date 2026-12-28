#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string transformString(string s, int k) {
        string rest = s;
        string out;
        while (!rest.empty()) {
            string window = rest.substr(0, k);
            char smallest = *min_element(window.begin(), window.end());
            int spot = window.find(smallest);
            rest.erase(spot, 1);
            out.push_back(smallest);
        }
        return out;
    }
};
