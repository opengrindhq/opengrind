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
        const vector<string> none;
        while (!stack.empty()) {
            string name = stack.back();
            stack.pop_back();
            if (!dead.count(name)) order.push_back(name);
            auto it = children.find(name);
            const vector<string>& kids = it == children.end() ? none : it->second;
            // Reversed, so the eldest child is on top of the stack and is walked first.
            for (int i = (int)kids.size() - 1; i >= 0; i--) stack.push_back(kids[i]);
        }
        return order;
    }
};
