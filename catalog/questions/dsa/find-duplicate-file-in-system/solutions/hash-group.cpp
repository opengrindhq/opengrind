#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> findDuplicate(vector<string>& paths) {
        unordered_map<string, vector<string>> byContent;
        vector<string> order;
        for (const string& line : paths) {
            size_t space = line.find(' ');
            string directory = line.substr(0, space);
            size_t pos = space;
            while (pos != string::npos) {
                size_t start = pos + 1;
                size_t next = line.find(' ', start);
                string item = line.substr(start, next == string::npos ? string::npos : next - start);
                size_t open = item.find('(');
                string name = item.substr(0, open);
                string content = item.substr(open + 1, item.size() - open - 2);
                if (!byContent.count(content)) order.push_back(content);
                byContent[content].push_back(directory + "/" + name);
                pos = next;
            }
        }
        vector<vector<string>> result;
        for (const string& content : order) {
            if (byContent[content].size() > 1) result.push_back(byContent[content]);
        }
        return result;
    }
};
