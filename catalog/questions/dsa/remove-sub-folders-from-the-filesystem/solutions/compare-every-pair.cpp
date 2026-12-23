#include <string>
#include <vector>

using namespace std;

class Solution {
public:
    vector<string> removeSubfolders(vector<string>& folder) {
        vector<string> kept;
        for (size_t i = 0; i < folder.size(); i++) {
            const string& path = folder[i];
            bool inside = false;
            for (size_t j = 0; j < folder.size(); j++) {
                const string& other = folder[j];
                if (path.rfind(other + "/", 0) == 0) {
                    inside = true;
                    break;
                }
            }
            if (!inside) {
                kept.push_back(path);
            }
        }
        return kept;
    }
};
