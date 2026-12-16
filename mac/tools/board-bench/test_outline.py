"""Tests for the drawer's outline and its minimal replies. Run: python -m unittest discover -s mac/tools/board-bench -p 'test_*.py'

The outline and the replies are made by code from formats/figure.schema.json, so these tests read the schema too: what they
prove holds for whatever the schema says, with no form, field or word typed in here.
"""
import json
import re
import sys
import unittest
from pathlib import Path
from unittest import mock

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import sheet  # noqa: E402
from test_sheet import Folder, LIBRARY  # noqa: E402

ff = sheet.ff
DEFS = sheet.DEFS
DRAWER_ROOMS = [r for r in sheet.ROOMS if r != "interview"]


def reached():
    """Every named object or list of the schema that the drawer's reply reaches, with the drawn object itself."""
    out, queue = {}, ["drawn"]
    while queue:
        name = queue.pop()
        if name in out or name in sheet.NAMED_TEXTS:
            continue
        out[name] = DEFS[name]
        queue += re.findall(r'"#/\$defs/([A-Za-z]+)"', json.dumps(DEFS[name]))
    return out


def objects(node):
    """Every object with properties inside a schema node, the node first; a $ref is not followed."""
    if isinstance(node, dict):
        if node.get("type") == "object" and "properties" in node:
            yield node
        for value in node.values():
            yield from objects(value)
    elif isinstance(node, list):
        for value in node:
            yield from objects(value)


def schema_words():
    """Every key, schema name and closed word: all a meta-token may be."""
    words = set(DEFS)
    for node in DEFS.values():
        for obj in objects(node):
            words |= set(obj["properties"])
        text = json.dumps(node)
        for enum in re.findall(r'"enum": (\[[^\]]*\])', text):
            words |= {str(w) for w in json.loads(enum)}
    return words


def strings(value):
    if isinstance(value, str):
        yield value
    elif isinstance(value, dict):
        for v in value.values():
            yield from strings(v)
    elif isinstance(value, list):
        for v in value:
            yield from strings(v)


def without(value, path):
    """A copy of value with the key or list item at path taken out."""
    value = json.loads(json.dumps(value))
    holder = value
    for step in path[:-1]:
        holder = holder[step]
    del holder[path[-1]]
    return value


def places(value, path=()):
    """Every key and list item of a value, by path."""
    if isinstance(value, dict):
        for k, v in value.items():
            yield path + (k,)
            yield from places(v, path + (k,))
    elif isinstance(value, list):
        for i, v in enumerate(value):
            yield path + (i,)
            yield from places(v, path + (i,))


class Outline(unittest.TestCase):
    def setUp(self):
        self.text = sheet.outline_text()
        self.lines = {line.split(": ", 1)[0]: line.split(": ", 1)[1] for line in self.text.splitlines()[1:] if ": " in line}

    def test_the_forms_are_the_schemas_closed_list_and_no_other(self):
        forms = DEFS["drawn"]["properties"]["form"]["enum"]
        self.assertTrue(self.lines["FORM"].startswith("|".join(forms) + ". No other word is a form."))
        self.assertIn("form: FORM,", self.lines["REPLY"])
        self.assertIn("FORM: BODY", self.lines["REPLY"])
        for form in forms:
            self.assertNotIn(f"{form}?:", self.lines["REPLY"])   # the bodies are folded into one key, never listed as fields

    def test_every_object_the_reply_reaches_is_outlined_with_every_field(self):
        for name, node in reached().items():
            line = self.lines["REPLY" if name == "drawn" else sheet.meta(name)]
            for obj in objects(node):
                for key in obj["properties"]:
                    if name == "drawn" and key in sheet.FORM_WORDS:
                        continue
                    if obj["properties"][key].get("drawer") is False:   # a writer's field: the drawer isn't told of it
                        self.assertNotRegex(line, rf"(?:\{{|, ){re.escape(key)}\??: ", f"{name}.{key}")
                        continue
                    mark = "" if key in obj.get("required", []) else "?"
                    self.assertRegex(line, rf"(?:\{{|, ){re.escape(key)}{re.escape(mark)}: ", f"{name}.{key}")

    def test_every_closed_word_is_listed_where_its_field_is(self):
        for name, node in reached().items():
            for enum in re.findall(r'"enum": (\[[^\]]*\])', json.dumps(node)):
                words = json.loads(enum)
                if words != sheet.FORM_WORDS:
                    self.assertIn("|".join(map(str, words)), self.lines["REPLY" if name == "drawn" else sheet.meta(name)])

    def test_every_meta_name_is_explained_or_outlined(self):
        names = set(re.findall(r"\b[A-Z][A-Z_]+\b", "\n".join(self.lines.values())))
        for name in names - {"FORM", "BODY", "REPLY", "A", "B", "X"}:
            self.assertTrue(name in self.lines or re.search(rf"\b{name}: ", self.text), name)

    def test_the_outline_holds_no_content(self):
        self.assertEqual(sheet.words_of(self.text) - sheet.fixed_words(), set())
        values = re.sub(r"\b[A-Z][A-Z_]+\b|matching \S+", "", "\n".join(self.lines.values()))
        self.assertEqual(re.findall(r"[0-9]", values), [], "a digit outside a pattern the schema states")

    def test_a_hidden_field_leaves_with_what_only_it_reaches(self):
        derive = next(k for k, v in DEFS["drawn"]["properties"].items() if v.get("$ref", "").endswith("/derive"))
        text = sheet.outline_text(frozenset({derive}))
        self.assertNotIn(f"{derive}?:", text)
        self.assertNotIn(sheet.meta("derive") + ":", text)
        self.assertNotIn(sheet.meta("formula") + ":", text)   # only a formula of derive is a formula
        self.assertIn("REPLY:", text)


class MinimalReplies(Folder):
    def test_every_form_has_one_and_the_drawer_check_passes_it(self):
        for room in DRAWER_ROOMS:
            for form in sheet.FORM_WORDS:
                fig = sheet.minimal_instance(form, room)
                self.assertIsNotNone(fig, f"{form} in a {room}")
                self.assertEqual(ff.drawn_problems(fig, None, room), [], f"{form} in a {room}")
                self.assertEqual((fig["form"], [k for k in fig if k in sheet.FORM_WORDS]), (form, [form]))

    def test_every_value_is_a_meta_token(self):
        words = schema_words()
        for form in sheet.FORM_WORDS:
            fig = sheet.minimal_instance(form)
            self.assertNotRegex(json.dumps(fig), r"[0-9]", form)
            for text in strings(fig):
                self.assertLessEqual(set(re.findall(r"[A-Za-z]+", text)), words, f"{form}: {text}")

    def test_each_is_minimal_every_key_and_item_is_needed(self):
        for form in sheet.FORM_WORDS:
            fig = sheet.minimal_instance(form)
            for path in places(fig):
                if path == ("form",):
                    continue
                self.assertNotEqual(ff.drawn_problems(without(fig, path), None, "lesson"), [], f"{form} without {path}")

    def test_a_question_with_tests_is_shown_no_value_field_and_no_bound_reply(self):
        q = self.code_question()
        context = q.context()
        for room in DRAWER_ROOMS:
            shown = sheet.allowed_instances(room, context)
            for fig in shown:
                self.assertEqual(ff.drawn_problems(fig, context, room), [])
            self.assertNotIn("{{", json.dumps(shown))   # a drawer here binds nothing, so no reply that binds is shown
            hidden = sheet.refused_fields(room, context)
            self.assertTrue({"given", "derive"} <= hidden, hidden)
            prompt = sheet.drawer_prompt(q, room, library=LIBRARY)
            self.assertNotIn("given?:", prompt)
            self.assertNotIn("\nDERIVE:", prompt)

    def test_a_question_with_neither_binds_its_placeholder_to_a_value_it_gives(self):
        q = self.bare_question()
        context = q.context()
        shown = sheet.allowed_instances("lesson", context)
        self.assertEqual([f["form"] for f in shown], sheet.FORM_WORDS)
        bound = [f for f in shown if "{{" in json.dumps(f)]
        self.assertTrue(bound)
        for fig in bound:
            names = [entry["name"] for entry in fig["given"]]
            self.assertTrue(all(ref.split(".")[1] in names for ref in re.findall(r"\{\{([^}]+)\}\}", json.dumps(fig))))
        self.assertEqual(sheet.refused_fields("lesson", context), frozenset())

    def test_a_question_with_estimates_is_shown_no_reply_that_names_one(self):
        q = self.design_question()
        context = q.context()
        shown = sheet.allowed_instances("lesson", context)
        self.assertTrue(shown)
        for fig in shown:
            self.assertEqual(ff.drawn_problems(fig, context, "lesson"), [])
            for e in context["estimates"]:
                self.assertNotIn(e, json.dumps(fig))
        self.assertIn("given", sheet.refused_fields("lesson", context))

    def test_an_interview_shows_none(self):
        for q in (self.code_question(), self.design_question(), self.bare_question()):
            self.assertEqual(sheet.allowed_instances("interview", q.context()), [])


class Budget(Folder):
    def test_the_prompt_keeps_to_its_budget(self):
        for q in (self.code_question(), self.design_question(), self.bare_question()):
            for room in DRAWER_ROOMS:
                prompt = sheet.drawer_prompt(q, room, library=LIBRARY)
                self.assertLessEqual(len(prompt), sheet.DRAWER_TOKENS * sheet.CHARACTERS_PER_TOKEN, f"{q.id} {room}")
                self.assertIn('\n{"id"', prompt)

    def test_with_no_room_left_the_outline_and_one_reply_stay(self):
        q = self.bare_question()
        with mock.patch.object(sheet, "DRAWER_TOKENS", 1):
            prompt = sheet.drawer_prompt(q, "lesson", library=LIBRARY)
        self.assertIn(sheet.outline_text(), prompt)
        self.assertEqual(prompt.count('\n{"id"'), 1)

    def test_the_replies_shown_are_the_first_the_question_allows_in_form_order(self):
        q = self.bare_question()
        allowed = [json.dumps(f, separators=(",", ":")) for f in sheet.allowed_instances("lesson", q.context())]
        prompt = sheet.drawer_prompt(q, "lesson", library=LIBRARY)
        shown = [line for line in prompt.splitlines() if line.startswith('{"id"')]
        self.assertEqual(shown, allowed[:len(shown)])


if __name__ == "__main__":
    unittest.main()
