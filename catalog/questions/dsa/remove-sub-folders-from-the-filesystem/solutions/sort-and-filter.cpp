#include <algorithm>
#include <string>
#include <vector>

using namespace std;

class Solution {
public:
    vector<string> removeSubfolders(vector<string>& folder) {
        sort(folder.begin(), folder.end());
        vector<string> res;
        for (const string& f : folder) {
            if (res.empty() || f.rfind(res.back() + "/", 0) != 0) {
                res.push_back(f);
            }
        }
        return res;
    }
};
