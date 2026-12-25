#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    string destCity(vector<vector<string>>& paths) {
        unordered_set<string> starts;
        for (auto& path : paths) {
            const string& start = path[0];
            starts.insert(start);
        }
        for (auto& path : paths) {
            const string& end = path[1];
            if (!starts.count(end)) return end;  // no path leaves this city
        }
        return "";
    }
};
