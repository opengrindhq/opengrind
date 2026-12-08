#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> accountsMerge(vector<vector<string>>& accounts) {
        map<string, string> parent;
        map<string, string> owner;
        auto root = [&parent](string email) {
            while (parent[email] != email) {
                parent[email] = parent[parent[email]];
                email = parent[email];
            }
            return email;
        };
        for (auto& account : accounts) {
            for (size_t j = 1; j < account.size(); j++) {
                const string& email = account[j];
                owner[email] = account[0];
                if (parent.find(email) == parent.end()) parent[email] = email;
                string first = root(account[1]);
                string other = root(email);
                if (first != other) parent[other] = first;
            }
        }
        map<string, vector<string>> groups;
        for (auto& entry : parent) groups[root(entry.first)].push_back(entry.first);
        vector<vector<string>> result;
        for (auto& group : groups) {
            vector<string> emails = group.second;
            sort(emails.begin(), emails.end());
            vector<string> merged = {owner[group.first]};
            merged.insert(merged.end(), emails.begin(), emails.end());
            result.push_back(merged);
        }
        return result;
    }
};
