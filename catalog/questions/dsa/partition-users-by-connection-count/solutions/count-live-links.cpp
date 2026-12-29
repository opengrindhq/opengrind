#include <map>
#include <set>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> partitionUsers(vector<vector<string>>& events, int n) {
        set<pair<string, string>> links;  // the pairs linked right now
        map<string, int> count;
        for (auto& e : events) {
            const string& a = e[1];
            const string& b = e[2];
            count.emplace(a, 0);  // every user named gets a place, linked or not
            count.emplace(b, 0);
            // One name for the pair, whichever user comes first.
            pair<string, string> key = a < b ? make_pair(a, b) : make_pair(b, a);
            if (e[0] == "CONNECT") {
                links.insert(key);
            } else {
                links.erase(key);
            }
        }
        for (auto& [first, second] : links) {
            count[first]++;
            count[second]++;
        }
        vector<string> fewer, more;
        for (auto& [user, total] : count) {
            if (total < n) {
                fewer.push_back(user);
            } else {
                more.push_back(user);
            }
        }
        return {fewer, more};
    }
};
