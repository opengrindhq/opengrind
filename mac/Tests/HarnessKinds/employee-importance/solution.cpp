class Solution {
public:
    int importance(vector<Employee*> employees, int id) {
        unordered_map<int, Employee*> byId;
        for (Employee* e : employees) byId[e->id] = e;
        return total(byId, id);
    }

private:
    int total(unordered_map<int, Employee*>& byId, int id) {
        int sum = byId[id]->importance;
        for (int s : byId[id]->subordinates) sum += total(byId, s);
        return sum;
    }
};
