import lucide from "@iconify-json/lucide/icons.json";

/*
 * Lucide icons, drawn as inline SVG at build time. Browse the names on https://lucide.dev/icons
 */

type Icon = { body: string };

const icons = lucide.icons as Record<string, Icon | undefined>;
// Old names of icons that Lucide has renamed
const aliases = lucide.aliases as Record<string, { parent: string } | undefined>;

function findIcon(name: string): Icon | undefined {
  return icons[name] ?? icons[aliases[name]?.parent ?? ""];
}

export function isIconName(name: string): boolean {
  return findIcon(name) !== undefined;
}

export function getIconBody(name: string): string {
  const icon = findIcon(name);
  if (!icon) {
    throw new Error(`Unknown Lucide icon "${name}". See https://lucide.dev/icons`);
  }
  return icon.body;
}
