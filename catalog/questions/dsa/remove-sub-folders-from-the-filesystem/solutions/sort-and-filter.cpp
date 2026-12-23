#include <algorithm>
#include <string>
#include <vector>

using namespace std;

class Solution {
public:
    vector<string> removeSubfolders(vector<string>& folder) {
        sort(folder.begin(), folder.end());
        vector<string> kept;
        for (const string& path : folder) {
            if (!kept.empty()) {
                string parent = kept.back() + "/";  // the slash keeps /apple out of /app
                if (path.rfind(parent, 0) == 0) {
                    continue;
                }
            }
            kept.push_back(path);
        }
        return kept;
    }
};
