#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> getFolderNames(vector<string>& names) {
        unordered_set<string> taken;
        unordered_map<string, int> nextK;  // the next suffix to try for each base name
        vector<string> result;
        for (const string& name : names) {
            if (!taken.count(name)) {
                taken.insert(name);
                result.push_back(name);
                continue;
            }
            int start = nextK.count(name) ? nextK[name] : 1;
            int k = start;
            string candidate = name + "(" + to_string(k) + ")";
            while (taken.count(candidate)) {
                k++;
                candidate = name + "(" + to_string(k) + ")";
            }
            nextK[name] = k + 1;
            taken.insert(candidate);
            result.push_back(candidate);
        }
        return result;
    }
};
