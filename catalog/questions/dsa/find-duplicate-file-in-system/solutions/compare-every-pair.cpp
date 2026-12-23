#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> findDuplicate(vector<string>& paths) {
        vector<pair<string, string>> files;
        for (const string& line : paths) {
            size_t space = line.find(' ');
            string directory = line.substr(0, space);
            while (space != string::npos) {
                size_t start = space + 1;
                size_t next = line.find(' ', start);
                string item = line.substr(start, next == string::npos ? string::npos : next - start);
                size_t open = item.find('(');
                // drop the closing bracket
                files.push_back({directory + "/" + item.substr(0, open), item.substr(open + 1, item.size() - open - 2)});
                space = next;
            }
        }
        vector<vector<string>> groups;
        vector<bool> taken(files.size(), false);
        for (size_t i = 0; i < files.size(); i++) {
            if (taken[i]) continue;  // already in an earlier file's group
            size_t first = i;
            const string& path = files[first].first;
            const string& content = files[first].second;
            vector<string> group = {path};
            for (size_t j = first + 1; j < files.size(); j++) {
                if (files[j].second == content) {
                    group.push_back(files[j].first);
                    taken[j] = true;
                }
            }
            if (group.size() > 1) groups.push_back(group);
        }
        return groups;
    }
};
