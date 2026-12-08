#include <map>
#include <set>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> partitionUsers(vector<vector<string>>& events, int n) {
        set<pair<string, string>> links;
        map<string, int> count;
        for (auto& e : events) {
            const string& a = e[1];
            const string& b = e[2];
            count.emplace(a, 0);
            count.emplace(b, 0);
            pair<string, string> key = a < b ? make_pair(a, b) : make_pair(b, a);
            if (e[0] == "CONNECT") {
                links.insert(key);
            } else {
                links.erase(key);
            }
        }
        for (auto& link : links) {
            count[link.first]++;
            count[link.second]++;
        }
        vector<string> fewer, more;
        for (auto& p : count) {
            if (p.second < n) {
                fewer.push_back(p.first);
            } else {
                more.push_back(p.first);
            }
        }
        return {fewer, more};
    }
};
