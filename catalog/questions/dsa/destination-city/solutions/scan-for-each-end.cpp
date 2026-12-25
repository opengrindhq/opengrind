#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string destCity(vector<vector<string>>& paths) {
        for (auto& path : paths) {
            const string& end = path[1];
            bool leaves = false;  // does any path leave this city?
            for (auto& other : paths) {
                const string& start = other[0];
                if (start == end) {
                    leaves = true;
                    break;
                }
            }
            if (!leaves) return end;
        }
        return "";
    }
};
