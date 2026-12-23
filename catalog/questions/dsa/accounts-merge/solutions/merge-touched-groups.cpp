#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> accountsMerge(vector<vector<string>>& accounts) {
        map<string, string> owner;
        vector<set<string>> groups;
        for (auto& account : accounts) {
            set<string> emails(account.begin() + 1, account.end());
            for (auto& email : emails) owner[email] = account[0];
            // Every group that shares an email with this account is the same person.
            vector<set<string>> touched;
            vector<set<string>> apart;
            for (auto& group : groups) {
                bool shares = false;
                for (auto& email : emails) shares = shares || group.count(email) > 0;
                if (shares) touched.push_back(move(group));
                else apart.push_back(move(group));
            }
            set<string> merged = emails;
            for (auto& group : touched) merged.insert(group.begin(), group.end());
            groups = move(apart);
            groups.push_back(merged);
        }
        vector<vector<string>> result;
        for (auto& group : groups) {
            vector<string> person = {owner[*group.begin()]};
            person.insert(person.end(), group.begin(), group.end());
            result.push_back(person);
        }
        return result;
    }
};
