#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Succession {
    string king;
    // Each parent's children, in birth order.
    unordered_map<string, vector<string>> children;
    unordered_set<string> dead;

public:
    Succession(string kingName) : king(kingName) {}

    void birth(string parentName, string childName) {
        children[parentName].push_back(childName);
    }

    void death(string name) {
        dead.insert(name);
    }

    vector<string> getInheritanceOrder() {
        vector<string> order;
        vector<string> stack{king};
        while (!stack.empty()) {
            string name = stack.back();
            stack.pop_back();
            if (!dead.count(name)) order.push_back(name);
            auto it = children.find(name);
            if (it != children.end()) {
                // Reversed, so the eldest child is on top of the stack and is walked first.
                for (auto r = it->second.rbegin(); r != it->second.rend(); ++r) stack.push_back(*r);
            }
        }
        return order;
    }
};
